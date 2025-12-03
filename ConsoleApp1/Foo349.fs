namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo349 = Foo of Foo348 | Bar

[<RequireQualifiedAccess>]
module Foo349 =
    let foo: Foo349 = Foo349.Foo Foo348.foo
