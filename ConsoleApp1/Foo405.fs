namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo405 =
    | Foo of Foo404
    | Bar

[<RequireQualifiedAccess>]
module Foo405 =
    let foo: Foo405 = Foo405.Foo Foo404.foo

    let tryGetFoo (foo: Foo405) : Foo404 option =
        match foo with
        | Foo405.Foo foo -> Some foo
        | Foo405.Bar -> None
