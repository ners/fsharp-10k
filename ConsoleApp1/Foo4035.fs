namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4035 =
    | Foo of Foo4034
    | Bar

[<RequireQualifiedAccess>]
module Foo4035 =
    let foo: Foo4035 = Foo4035.Foo Foo4034.foo

    let tryGetFoo (foo: Foo4035) : Foo4034 option =
        match foo with
        | Foo4035.Foo foo -> Some foo
        | Foo4035.Bar -> None
