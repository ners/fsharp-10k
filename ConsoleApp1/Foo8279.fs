namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8279 =
    | Foo of Foo8278
    | Bar

[<RequireQualifiedAccess>]
module Foo8279 =
    let foo: Foo8279 = Foo8279.Foo Foo8278.foo

    let tryGetFoo (foo: Foo8279) : Foo8278 option =
        match foo with
        | Foo8279.Foo foo -> Some foo
        | Foo8279.Bar -> None
