namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo188 = Foo of Foo187 | Bar

[<RequireQualifiedAccess>]
module Foo188 =
    let foo: Foo188 = Foo188.Foo Foo187.foo
