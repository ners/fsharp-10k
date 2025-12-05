namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo925 =
    | Foo of Foo924
    | Bar

[<RequireQualifiedAccess>]
module Foo925 =
    let foo: Foo925 = Foo925.Foo Foo924.foo

    let tryGetFoo (foo: Foo925) : Foo924 option =
        match foo with
        | Foo925.Foo foo -> Some foo
        | Foo925.Bar -> None
