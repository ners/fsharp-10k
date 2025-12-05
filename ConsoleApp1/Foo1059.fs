namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1059 =
    | Foo of Foo1058
    | Bar

[<RequireQualifiedAccess>]
module Foo1059 =
    let foo: Foo1059 = Foo1059.Foo Foo1058.foo

    let tryGetFoo (foo: Foo1059) : Foo1058 option =
        match foo with
        | Foo1059.Foo foo -> Some foo
        | Foo1059.Bar -> None
