namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo246 =
    | Foo of Foo245
    | Bar

[<RequireQualifiedAccess>]
module Foo246 =
    let foo: Foo246 = Foo246.Foo Foo245.foo

    let tryGetFoo (foo: Foo246) : Foo245 option =
        match foo with
        | Foo246.Foo foo -> Some foo
        | Foo246.Bar -> None
