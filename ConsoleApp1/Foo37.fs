namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo37 =
    | Foo of Foo36
    | Bar

[<RequireQualifiedAccess>]
module Foo37 =
    let foo: Foo37 = Foo37.Foo Foo36.foo

    let tryGetFoo (foo: Foo37) : Foo36 option =
        match foo with
        | Foo37.Foo foo -> Some foo
        | Foo37.Bar -> None
