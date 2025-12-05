namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo293 =
    | Foo of Foo292
    | Bar

[<RequireQualifiedAccess>]
module Foo293 =
    let foo: Foo293 = Foo293.Foo Foo292.foo

    let tryGetFoo (foo: Foo293) : Foo292 option =
        match foo with
        | Foo293.Foo foo -> Some foo
        | Foo293.Bar -> None
