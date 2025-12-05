namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1143 =
    | Foo of Foo1142
    | Bar

[<RequireQualifiedAccess>]
module Foo1143 =
    let foo: Foo1143 = Foo1143.Foo Foo1142.foo

    let tryGetFoo (foo: Foo1143) : Foo1142 option =
        match foo with
        | Foo1143.Foo foo -> Some foo
        | Foo1143.Bar -> None
