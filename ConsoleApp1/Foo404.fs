namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo404 = Foo of Foo403 | Bar

[<RequireQualifiedAccess>]
module Foo404 =
    let foo: Foo404 = Foo404.Foo Foo403.foo
