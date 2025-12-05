namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8605 =
    | Foo of Foo8604
    | Bar

[<RequireQualifiedAccess>]
module Foo8605 =
    let foo: Foo8605 = Foo8605.Foo Foo8604.foo

    let tryGetFoo (foo: Foo8605) : Foo8604 option =
        match foo with
        | Foo8605.Foo foo -> Some foo
        | Foo8605.Bar -> None
