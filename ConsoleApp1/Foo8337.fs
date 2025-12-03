namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8337 = Foo of Foo8336 | Bar

[<RequireQualifiedAccess>]
module Foo8337 =
    let foo: Foo8337 = Foo8337.Foo Foo8336.foo
