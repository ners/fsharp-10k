namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo852 =
    | Foo of Foo851
    | Bar

[<RequireQualifiedAccess>]
module Foo852 =
    let foo: Foo852 = Foo852.Foo Foo851.foo

    let tryGetFoo (foo: Foo852) : Foo851 option =
        match foo with
        | Foo852.Foo foo -> Some foo
        | Foo852.Bar -> None
