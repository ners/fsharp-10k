namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8487 =
    | Foo of Foo8486
    | Bar

[<RequireQualifiedAccess>]
module Foo8487 =
    let foo: Foo8487 = Foo8487.Foo Foo8486.foo

    let tryGetFoo (foo: Foo8487) : Foo8486 option =
        match foo with
        | Foo8487.Foo foo -> Some foo
        | Foo8487.Bar -> None
