namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8292 =
    | Foo of Foo8291
    | Bar

[<RequireQualifiedAccess>]
module Foo8292 =
    let foo: Foo8292 = Foo8292.Foo Foo8291.foo

    let tryGetFoo (foo: Foo8292) : Foo8291 option =
        match foo with
        | Foo8292.Foo foo -> Some foo
        | Foo8292.Bar -> None
