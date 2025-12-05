namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1213 =
    | Foo of Foo1212
    | Bar

[<RequireQualifiedAccess>]
module Foo1213 =
    let foo: Foo1213 = Foo1213.Foo Foo1212.foo

    let tryGetFoo (foo: Foo1213) : Foo1212 option =
        match foo with
        | Foo1213.Foo foo -> Some foo
        | Foo1213.Bar -> None
