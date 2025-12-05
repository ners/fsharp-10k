namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo525 =
    | Foo of Foo524
    | Bar

[<RequireQualifiedAccess>]
module Foo525 =
    let foo: Foo525 = Foo525.Foo Foo524.foo

    let tryGetFoo (foo: Foo525) : Foo524 option =
        match foo with
        | Foo525.Foo foo -> Some foo
        | Foo525.Bar -> None
