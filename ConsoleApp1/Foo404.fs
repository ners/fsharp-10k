namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo404 =
    | Foo of Foo403
    | Bar

[<RequireQualifiedAccess>]
module Foo404 =
    let foo: Foo404 = Foo404.Foo Foo403.foo

    let tryGetFoo (foo: Foo404) : Foo403 option =
        match foo with
        | Foo404.Foo foo -> Some foo
        | Foo404.Bar -> None
