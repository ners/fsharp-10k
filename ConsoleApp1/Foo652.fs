namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo652 =
    | Foo of Foo651
    | Bar

[<RequireQualifiedAccess>]
module Foo652 =
    let foo: Foo652 = Foo652.Foo Foo651.foo

    let tryGetFoo (foo: Foo652) : Foo651 option =
        match foo with
        | Foo652.Foo foo -> Some foo
        | Foo652.Bar -> None
