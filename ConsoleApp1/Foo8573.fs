namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8573 =
    | Foo of Foo8572
    | Bar

[<RequireQualifiedAccess>]
module Foo8573 =
    let foo: Foo8573 = Foo8573.Foo Foo8572.foo

    let tryGetFoo (foo: Foo8573) : Foo8572 option =
        match foo with
        | Foo8573.Foo foo -> Some foo
        | Foo8573.Bar -> None
