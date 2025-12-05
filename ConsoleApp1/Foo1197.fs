namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1197 =
    | Foo of Foo1196
    | Bar

[<RequireQualifiedAccess>]
module Foo1197 =
    let foo: Foo1197 = Foo1197.Foo Foo1196.foo

    let tryGetFoo (foo: Foo1197) : Foo1196 option =
        match foo with
        | Foo1197.Foo foo -> Some foo
        | Foo1197.Bar -> None
