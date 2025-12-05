namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo830 =
    | Foo of Foo829
    | Bar

[<RequireQualifiedAccess>]
module Foo830 =
    let foo: Foo830 = Foo830.Foo Foo829.foo

    let tryGetFoo (foo: Foo830) : Foo829 option =
        match foo with
        | Foo830.Foo foo -> Some foo
        | Foo830.Bar -> None
