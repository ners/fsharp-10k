namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8567 = Foo of Foo8566 | Bar

[<RequireQualifiedAccess>]
module Foo8567 =
    let foo: Foo8567 = Foo8567.Foo Foo8566.foo
