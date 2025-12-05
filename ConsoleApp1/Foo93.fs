namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo93 =
    | Foo of Foo92
    | Bar

[<RequireQualifiedAccess>]
module Foo93 =
    let foo: Foo93 = Foo93.Foo Foo92.foo

    let tryGetFoo (foo: Foo93) : Foo92 option =
        match foo with
        | Foo93.Foo foo -> Some foo
        | Foo93.Bar -> None
