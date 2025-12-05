namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1154 =
    | Foo of Foo1153
    | Bar

[<RequireQualifiedAccess>]
module Foo1154 =
    let foo: Foo1154 = Foo1154.Foo Foo1153.foo

    let tryGetFoo (foo: Foo1154) : Foo1153 option =
        match foo with
        | Foo1154.Foo foo -> Some foo
        | Foo1154.Bar -> None
