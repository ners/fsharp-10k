namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8544 =
    | Foo of Foo8543
    | Bar

[<RequireQualifiedAccess>]
module Foo8544 =
    let foo: Foo8544 = Foo8544.Foo Foo8543.foo

    let tryGetFoo (foo: Foo8544) : Foo8543 option =
        match foo with
        | Foo8544.Foo foo -> Some foo
        | Foo8544.Bar -> None
