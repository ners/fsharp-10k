namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8764 =
    | Foo of Foo8763
    | Bar

[<RequireQualifiedAccess>]
module Foo8764 =
    let foo: Foo8764 = Foo8764.Foo Foo8763.foo

    let tryGetFoo (foo: Foo8764) : Foo8763 option =
        match foo with
        | Foo8764.Foo foo -> Some foo
        | Foo8764.Bar -> None
