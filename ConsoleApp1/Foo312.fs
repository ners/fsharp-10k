namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo312 =
    | Foo of Foo311
    | Bar

[<RequireQualifiedAccess>]
module Foo312 =
    let foo: Foo312 = Foo312.Foo Foo311.foo

    let tryGetFoo (foo: Foo312) : Foo311 option =
        match foo with
        | Foo312.Foo foo -> Some foo
        | Foo312.Bar -> None
