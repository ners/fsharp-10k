namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2030 =
    | Foo of Foo2029
    | Bar

[<RequireQualifiedAccess>]
module Foo2030 =
    let foo: Foo2030 = Foo2030.Foo Foo2029.foo

    let tryGetFoo (foo: Foo2030) : Foo2029 option =
        match foo with
        | Foo2030.Foo foo -> Some foo
        | Foo2030.Bar -> None
