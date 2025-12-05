namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1260 =
    | Foo of Foo1259
    | Bar

[<RequireQualifiedAccess>]
module Foo1260 =
    let foo: Foo1260 = Foo1260.Foo Foo1259.foo

    let tryGetFoo (foo: Foo1260) : Foo1259 option =
        match foo with
        | Foo1260.Foo foo -> Some foo
        | Foo1260.Bar -> None
