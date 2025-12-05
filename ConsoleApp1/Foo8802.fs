namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8802 =
    | Foo of Foo8801
    | Bar

[<RequireQualifiedAccess>]
module Foo8802 =
    let foo: Foo8802 = Foo8802.Foo Foo8801.foo

    let tryGetFoo (foo: Foo8802) : Foo8801 option =
        match foo with
        | Foo8802.Foo foo -> Some foo
        | Foo8802.Bar -> None
