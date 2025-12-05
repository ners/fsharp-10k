namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo94 =
    | Foo of Foo93
    | Bar

[<RequireQualifiedAccess>]
module Foo94 =
    let foo: Foo94 = Foo94.Foo Foo93.foo

    let tryGetFoo (foo: Foo94) : Foo93 option =
        match foo with
        | Foo94.Foo foo -> Some foo
        | Foo94.Bar -> None
