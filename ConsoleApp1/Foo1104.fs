namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1104 =
    | Foo of Foo1103
    | Bar

[<RequireQualifiedAccess>]
module Foo1104 =
    let foo: Foo1104 = Foo1104.Foo Foo1103.foo

    let tryGetFoo (foo: Foo1104) : Foo1103 option =
        match foo with
        | Foo1104.Foo foo -> Some foo
        | Foo1104.Bar -> None
