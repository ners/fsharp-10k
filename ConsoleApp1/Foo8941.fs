namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8941 = Foo of Foo8940 | Bar

[<RequireQualifiedAccess>]
module Foo8941 =
    let foo: Foo8941 = Foo8941.Foo Foo8940.foo
