namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4867 =
    | Foo of Foo4866
    | Bar

[<RequireQualifiedAccess>]
module Foo4867 =
    let foo: Foo4867 = Foo4867.Foo Foo4866.foo

    let tryGetFoo (foo: Foo4867) : Foo4866 option =
        match foo with
        | Foo4867.Foo foo -> Some foo
        | Foo4867.Bar -> None
