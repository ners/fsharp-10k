namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1035 =
    | Foo of Foo1034
    | Bar

[<RequireQualifiedAccess>]
module Foo1035 =
    let foo: Foo1035 = Foo1035.Foo Foo1034.foo

    let tryGetFoo (foo: Foo1035) : Foo1034 option =
        match foo with
        | Foo1035.Foo foo -> Some foo
        | Foo1035.Bar -> None
