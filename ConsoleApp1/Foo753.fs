namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo753 =
    | Foo of Foo752
    | Bar

[<RequireQualifiedAccess>]
module Foo753 =
    let foo: Foo753 = Foo753.Foo Foo752.foo

    let tryGetFoo (foo: Foo753) : Foo752 option =
        match foo with
        | Foo753.Foo foo -> Some foo
        | Foo753.Bar -> None
