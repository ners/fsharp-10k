namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo653 =
    | Foo of Foo652
    | Bar

[<RequireQualifiedAccess>]
module Foo653 =
    let foo: Foo653 = Foo653.Foo Foo652.foo

    let tryGetFoo (foo: Foo653) : Foo652 option =
        match foo with
        | Foo653.Foo foo -> Some foo
        | Foo653.Bar -> None
