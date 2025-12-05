namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1015 =
    | Foo of Foo1014
    | Bar

[<RequireQualifiedAccess>]
module Foo1015 =
    let foo: Foo1015 = Foo1015.Foo Foo1014.foo

    let tryGetFoo (foo: Foo1015) : Foo1014 option =
        match foo with
        | Foo1015.Foo foo -> Some foo
        | Foo1015.Bar -> None
