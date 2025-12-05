namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo311 =
    | Foo of Foo310
    | Bar

[<RequireQualifiedAccess>]
module Foo311 =
    let foo: Foo311 = Foo311.Foo Foo310.foo

    let tryGetFoo (foo: Foo311) : Foo310 option =
        match foo with
        | Foo311.Foo foo -> Some foo
        | Foo311.Bar -> None
