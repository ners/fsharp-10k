namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4866 =
    | Foo of Foo4865
    | Bar

[<RequireQualifiedAccess>]
module Foo4866 =
    let foo: Foo4866 = Foo4866.Foo Foo4865.foo

    let tryGetFoo (foo: Foo4866) : Foo4865 option =
        match foo with
        | Foo4866.Foo foo -> Some foo
        | Foo4866.Bar -> None
