namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo760 =
    | Foo of Foo759
    | Bar

[<RequireQualifiedAccess>]
module Foo760 =
    let foo: Foo760 = Foo760.Foo Foo759.foo

    let tryGetFoo (foo: Foo760) : Foo759 option =
        match foo with
        | Foo760.Foo foo -> Some foo
        | Foo760.Bar -> None
