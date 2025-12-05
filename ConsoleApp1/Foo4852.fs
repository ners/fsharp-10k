namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4852 =
    | Foo of Foo4851
    | Bar

[<RequireQualifiedAccess>]
module Foo4852 =
    let foo: Foo4852 = Foo4852.Foo Foo4851.foo

    let tryGetFoo (foo: Foo4852) : Foo4851 option =
        match foo with
        | Foo4852.Foo foo -> Some foo
        | Foo4852.Bar -> None
