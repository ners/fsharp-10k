namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1010 =
    | Foo of Foo1009
    | Bar

[<RequireQualifiedAccess>]
module Foo1010 =
    let foo: Foo1010 = Foo1010.Foo Foo1009.foo

    let tryGetFoo (foo: Foo1010) : Foo1009 option =
        match foo with
        | Foo1010.Foo foo -> Some foo
        | Foo1010.Bar -> None
