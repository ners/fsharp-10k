namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4077 =
    | Foo of Foo4076
    | Bar

[<RequireQualifiedAccess>]
module Foo4077 =
    let foo: Foo4077 = Foo4077.Foo Foo4076.foo

    let tryGetFoo (foo: Foo4077) : Foo4076 option =
        match foo with
        | Foo4077.Foo foo -> Some foo
        | Foo4077.Bar -> None
