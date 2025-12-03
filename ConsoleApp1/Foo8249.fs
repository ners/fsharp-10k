namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8249 = Foo of Foo8248 | Bar

[<RequireQualifiedAccess>]
module Foo8249 =
    let foo: Foo8249 = Foo8249.Foo Foo8248.foo
