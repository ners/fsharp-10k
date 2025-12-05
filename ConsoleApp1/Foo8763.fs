namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8763 =
    | Foo of Foo8762
    | Bar

[<RequireQualifiedAccess>]
module Foo8763 =
    let foo: Foo8763 = Foo8763.Foo Foo8762.foo

    let tryGetFoo (foo: Foo8763) : Foo8762 option =
        match foo with
        | Foo8763.Foo foo -> Some foo
        | Foo8763.Bar -> None
