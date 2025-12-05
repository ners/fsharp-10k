namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1072 =
    | Foo of Foo1071
    | Bar

[<RequireQualifiedAccess>]
module Foo1072 =
    let foo: Foo1072 = Foo1072.Foo Foo1071.foo

    let tryGetFoo (foo: Foo1072) : Foo1071 option =
        match foo with
        | Foo1072.Foo foo -> Some foo
        | Foo1072.Bar -> None
