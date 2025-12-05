namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo292 =
    | Foo of Foo291
    | Bar

[<RequireQualifiedAccess>]
module Foo292 =
    let foo: Foo292 = Foo292.Foo Foo291.foo

    let tryGetFoo (foo: Foo292) : Foo291 option =
        match foo with
        | Foo292.Foo foo -> Some foo
        | Foo292.Bar -> None
