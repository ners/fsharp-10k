namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8753 =
    | Foo of Foo8752
    | Bar

[<RequireQualifiedAccess>]
module Foo8753 =
    let foo: Foo8753 = Foo8753.Foo Foo8752.foo

    let tryGetFoo (foo: Foo8753) : Foo8752 option =
        match foo with
        | Foo8753.Foo foo -> Some foo
        | Foo8753.Bar -> None
