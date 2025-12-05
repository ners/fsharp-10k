namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6407 =
    | Foo of Foo6406
    | Bar

[<RequireQualifiedAccess>]
module Foo6407 =
    let foo: Foo6407 = Foo6407.Foo Foo6406.foo

    let tryGetFoo (foo: Foo6407) : Foo6406 option =
        match foo with
        | Foo6407.Foo foo -> Some foo
        | Foo6407.Bar -> None
