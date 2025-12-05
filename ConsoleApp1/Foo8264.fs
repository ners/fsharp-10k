namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8264 =
    | Foo of Foo8263
    | Bar

[<RequireQualifiedAccess>]
module Foo8264 =
    let foo: Foo8264 = Foo8264.Foo Foo8263.foo

    let tryGetFoo (foo: Foo8264) : Foo8263 option =
        match foo with
        | Foo8264.Foo foo -> Some foo
        | Foo8264.Bar -> None
