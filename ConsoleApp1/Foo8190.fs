namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8190 = Foo of Foo8189 | Bar

[<RequireQualifiedAccess>]
module Foo8190 =
    let foo: Foo8190 = Foo8190.Foo Foo8189.foo
