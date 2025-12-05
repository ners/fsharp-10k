namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8834 =
    | Foo of Foo8833
    | Bar

[<RequireQualifiedAccess>]
module Foo8834 =
    let foo: Foo8834 = Foo8834.Foo Foo8833.foo

    let tryGetFoo (foo: Foo8834) : Foo8833 option =
        match foo with
        | Foo8834.Foo foo -> Some foo
        | Foo8834.Bar -> None
