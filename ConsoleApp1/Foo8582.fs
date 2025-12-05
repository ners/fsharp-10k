namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8582 =
    | Foo of Foo8581
    | Bar

[<RequireQualifiedAccess>]
module Foo8582 =
    let foo: Foo8582 = Foo8582.Foo Foo8581.foo

    let tryGetFoo (foo: Foo8582) : Foo8581 option =
        match foo with
        | Foo8582.Foo foo -> Some foo
        | Foo8582.Bar -> None
