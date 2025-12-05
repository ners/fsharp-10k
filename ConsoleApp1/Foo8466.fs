namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8466 =
    | Foo of Foo8465
    | Bar

[<RequireQualifiedAccess>]
module Foo8466 =
    let foo: Foo8466 = Foo8466.Foo Foo8465.foo

    let tryGetFoo (foo: Foo8466) : Foo8465 option =
        match foo with
        | Foo8466.Foo foo -> Some foo
        | Foo8466.Bar -> None
