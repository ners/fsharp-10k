namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8381 =
    | Foo of Foo8380
    | Bar

[<RequireQualifiedAccess>]
module Foo8381 =
    let foo: Foo8381 = Foo8381.Foo Foo8380.foo

    let tryGetFoo (foo: Foo8381) : Foo8380 option =
        match foo with
        | Foo8381.Foo foo -> Some foo
        | Foo8381.Bar -> None
