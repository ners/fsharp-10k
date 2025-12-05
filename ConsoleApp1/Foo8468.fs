namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8468 =
    | Foo of Foo8467
    | Bar

[<RequireQualifiedAccess>]
module Foo8468 =
    let foo: Foo8468 = Foo8468.Foo Foo8467.foo

    let tryGetFoo (foo: Foo8468) : Foo8467 option =
        match foo with
        | Foo8468.Foo foo -> Some foo
        | Foo8468.Bar -> None
