namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8683 =
    | Foo of Foo8682
    | Bar

[<RequireQualifiedAccess>]
module Foo8683 =
    let foo: Foo8683 = Foo8683.Foo Foo8682.foo

    let tryGetFoo (foo: Foo8683) : Foo8682 option =
        match foo with
        | Foo8683.Foo foo -> Some foo
        | Foo8683.Bar -> None
