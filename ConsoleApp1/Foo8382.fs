namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8382 =
    | Foo of Foo8381
    | Bar

[<RequireQualifiedAccess>]
module Foo8382 =
    let foo: Foo8382 = Foo8382.Foo Foo8381.foo

    let tryGetFoo (foo: Foo8382) : Foo8381 option =
        match foo with
        | Foo8382.Foo foo -> Some foo
        | Foo8382.Bar -> None
