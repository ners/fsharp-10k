namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8852 =
    | Foo of Foo8851
    | Bar

[<RequireQualifiedAccess>]
module Foo8852 =
    let foo: Foo8852 = Foo8852.Foo Foo8851.foo

    let tryGetFoo (foo: Foo8852) : Foo8851 option =
        match foo with
        | Foo8852.Foo foo -> Some foo
        | Foo8852.Bar -> None
